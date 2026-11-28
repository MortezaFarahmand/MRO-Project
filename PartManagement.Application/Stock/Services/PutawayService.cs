using PartManagement.Application.Contracts.Stock.DTOs;
using PartManagement.Application.Contracts.Stock.Putaway;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Stock.Services
{
    public class PutawayService : IPutawayService
    {
        private readonly IStoreRepository _storeRepository;
        private readonly IStoreZoneRepository _zoneRepository;

        public PutawayService(IStoreRepository storeRepository, IStoreZoneRepository zoneRepository)
        {
            _storeRepository = storeRepository;
            _zoneRepository = zoneRepository;
        }



        public PutawayResultDto Suggest(PutawayRequestDto request)
        {
            var store = _storeRepository.GetWithDetails(request.StoreId);
            if (store == null)
                return PutawayResultDto.Fail("انبار یافت نشد.");

            store.EnsureDefaultPolicies();
            var policy = store.PlacementPolicy;
            if (policy == null || !policy.HasAnyActive)
                return PutawayResultDto.Fail("سیاست چیدمان فعالی برای این انبار تعریف نشده است.");

            var zones = _zoneRepository.GetByStore(request.StoreId)
                .Where(z => z.IsActive)
                .ToList();

            // فیلتر نوع Zone هدف (اختیاری)
            if (request.TargetZoneTypes != null && request.TargetZoneTypes.Any())
                zones = zones.Where(z => request.TargetZoneTypes.Contains(z.ZoneType)).ToList();

            if (request.CandidateZoneIds != null && request.CandidateZoneIds.Any())
                zones = zones.Where(z => request.CandidateZoneIds.Contains(z.Id)).ToList();

            if (!zones.Any())
                return PutawayResultDto.Fail("Zone فعالی مطابق فیلترها یافت نشد.");

            var ordered = policy.GetActiveOrdered();
            var scores = zones.Select(z => new PutawayZoneScoreDto
            {
                ZoneId = z.Id,
                Code = z.Code,
                Name = z.Name,
                Score = 0
            }).ToList();

            // 1) Hard – Mandatory
            foreach (var criterion in ordered.Where(c => c.IsMandatory))
            {
                foreach (var item in scores.Where(s => !s.Eliminated))
                {
                    var zone = zones.First(z => z.Id == item.ZoneId);
                    if (!PassesHard(criterion.Type, zone, request, out var reason))
                    {
                        item.Eliminated = true;
                        item.EliminateReason = reason;
                    }
                }

                if (scores.All(s => s.Eliminated))
                    return PutawayResultDto.Fail(
                        $"هیچ Zoneی با معیار اجباری «{criterion.Type}» سازگار نیست.");
            }

            // 2) Soft – Suggested / Warning (پاداش + جریمه)
            foreach (var item in scores.Where(s => !s.Eliminated))
            {
                var zone = zones.First(z => z.Id == item.ZoneId);
                var score = 0;
                foreach (var criterion in ordered.Where(c => c.IsActive && !c.IsMandatory))
                    score += SoftScore(criterion, zone, request);
                item.Score = score;
            }

            var best = scores
                .Where(s => !s.Eliminated)
                .OrderByDescending(s => s.Score)
                .ThenBy(s => s.Code)
                .FirstOrDefault();

            if (best == null)
                return PutawayResultDto.Fail("Zone مناسبی یافت نشد.");

            return PutawayResultDto.Ok(best.ZoneId, best.Code, scores);
        }

        private static bool PassesHard(
            CriterionType type,
            StoreZone zone,
            PutawayRequestDto req,
            out string reason)
        {
            reason = null;
            switch (type)
            {
                case CriterionType.HazardClass:
                    if (req.IsHazardous && !zone.AllowsHazardous)
                    {
                        reason = "این Zone نگهداری مواد خطرناک را پشتیبانی نمی‌کند.";
                        return false;
                    }
                    return true;

                case CriterionType.EsdSensitive:
                    if (req.IsEsdSensitive && !zone.SupportsEsd)
                    {
                        reason = "این Zone مناسب قطعات حساس به ESD نیست.";
                        return false;
                    }
                    return true;

                case CriterionType.ShelfLife:
                    if (req.HasShelfLife && !zone.SupportsShelfLife)
                    {
                        reason = "این Zone برای اقلام دارای عمر مفید / FEFO مناسب نیست.";
                        return false;
                    }
                    return true;

                case CriterionType.AtaChapter:
                    if (req.AtaChapterId.HasValue && zone.AtaChapterId.HasValue
                        && zone.AtaChapterId != req.AtaChapterId)
                    {
                        reason = "فصل ATA این Zone با قطعه یکسان نیست.";
                        return false;
                    }
                    return true;

                case CriterionType.AircraftModel:
                    if (req.AircraftModelId.HasValue && zone.AircraftModelId.HasValue
                        && zone.AircraftModelId != req.AircraftModelId)
                    {
                        reason = "مدل هواپیمای Zone با قطعه یکسان نیست.";
                        return false;
                    }
                    return true;

                case CriterionType.PartPhysical:
                    if (req.WeightKg.HasValue && zone.MaxWeightKg.HasValue
                        && req.WeightKg > zone.MaxWeightKg)
                    {
                        reason = "وزن قطعه از حداکثر وزن مجاز Zone بیشتر است.";
                        return false;
                    }
                    if (req.VolumeM3.HasValue && zone.MaxVolumeM3.HasValue
                        && req.VolumeM3 > zone.MaxVolumeM3)
                    {
                        reason = "حجم قطعه از حداکثر حجم مجاز Zone بیشتر است.";
                        return false;
                    }
                    return true;

                case CriterionType.KeywordGroup:
                    if (!string.IsNullOrWhiteSpace(req.KeywordGroup)
                        && !string.IsNullOrWhiteSpace(zone.KeywordGroup)
                        && !string.Equals(zone.KeywordGroup, req.KeywordGroup, StringComparison.OrdinalIgnoreCase))
                    {
                        reason = "گروه کلیدواژه Zone با قطعه یکسان نیست.";
                        return false;
                    }
                    return true;

                case CriterionType.EnvironmentalClass:
                    // در صورت داشتن مقدار روی Request می‌توان سخت‌گیر شد؛ فعلاً عبور
                    return true;

                case CriterionType.LocationKind:
                    return true;

                case CriterionType.StockType:
                    if (req.StockTypeId.HasValue && zone.DefaultStockTypeId.HasValue
                        && zone.DefaultStockTypeId != req.StockTypeId)
                    {
                        reason = "نوع موجودی پیش‌فرض Zone با قطعه سازگار نیست.";
                        return false;
                    }
                    return true;

                default:
                    return true;
            }
        }

        /// <summary>
        /// پاداش برای تطابق، جریمه برای عدم تطابق وقتی Zone محدودیت دارد، صفر وقتی Zone خنثی است.
        /// </summary>
        private static int SoftScore(
            PlacementCriterion criterion,
            StoreZone zone,
            PutawayRequestDto req)
        {
            var baseWeight = criterion.Enforcement switch
            {
                CriterionEnforcement.Warning => 100,
                CriterionEnforcement.Suggested => 50,
                _ => 20
            };

            // Priority کوچکتر → وزن بیشتر
            var weight = Math.Max(1, baseWeight / Math.Max(1, criterion.Priority));

            var outcome = EvaluateMatch(criterion.Type, zone, req);

            return outcome switch
            {
                MatchOutcome.Match => weight,          // پاداش
                MatchOutcome.Mismatch => -weight,      // جریمه
                _ => 0                                 // خنثی (Zone بدون محدودیت)
            };
        }

        private enum MatchOutcome { Neutral, Match, Mismatch }

        private static MatchOutcome EvaluateMatch(CriterionType type, StoreZone z, PutawayRequestDto r)
        {
            switch (type)
            {
                case CriterionType.AtaChapter:
                    if (!r.AtaChapterId.HasValue || !z.AtaChapterId.HasValue) return MatchOutcome.Neutral;
                    return z.AtaChapterId == r.AtaChapterId ? MatchOutcome.Match : MatchOutcome.Mismatch;

                case CriterionType.AircraftModel:
                    if (!r.AircraftModelId.HasValue || !z.AircraftModelId.HasValue) return MatchOutcome.Neutral;
                    return z.AircraftModelId == r.AircraftModelId ? MatchOutcome.Match : MatchOutcome.Mismatch;

                case CriterionType.KeywordGroup:
                    if (string.IsNullOrWhiteSpace(r.KeywordGroup) || string.IsNullOrWhiteSpace(z.KeywordGroup))
                        return MatchOutcome.Neutral;
                    return string.Equals(z.KeywordGroup, r.KeywordGroup, StringComparison.OrdinalIgnoreCase)
                        ? MatchOutcome.Match : MatchOutcome.Mismatch;

                case CriterionType.HazardClass:
                    if (!r.IsHazardous) return MatchOutcome.Neutral;
                    return z.AllowsHazardous ? MatchOutcome.Match : MatchOutcome.Mismatch;

                case CriterionType.EsdSensitive:
                    if (!r.IsEsdSensitive) return MatchOutcome.Neutral;
                    return z.SupportsEsd ? MatchOutcome.Match : MatchOutcome.Mismatch;

                case CriterionType.ShelfLife:
                    if (!r.HasShelfLife) return MatchOutcome.Neutral;
                    return z.SupportsShelfLife ? MatchOutcome.Match : MatchOutcome.Mismatch;

                case CriterionType.PartPhysical:
                    {
                        bool hasLimit = z.MaxWeightKg.HasValue || z.MaxVolumeM3.HasValue;
                        if (!hasLimit || (!r.WeightKg.HasValue && !r.VolumeM3.HasValue))
                            return MatchOutcome.Neutral;

                        bool ok =
                            (!r.WeightKg.HasValue || !z.MaxWeightKg.HasValue || r.WeightKg <= z.MaxWeightKg) &&
                            (!r.VolumeM3.HasValue || !z.MaxVolumeM3.HasValue || r.VolumeM3 <= z.MaxVolumeM3);
                        return ok ? MatchOutcome.Match : MatchOutcome.Mismatch;
                    }

                case CriterionType.StockType:
                    if (!r.StockTypeId.HasValue || !z.DefaultStockTypeId.HasValue) return MatchOutcome.Neutral;
                    return z.DefaultStockTypeId == r.StockTypeId ? MatchOutcome.Match : MatchOutcome.Mismatch;

                default:
                    return MatchOutcome.Neutral;
            }
        }
    }
}