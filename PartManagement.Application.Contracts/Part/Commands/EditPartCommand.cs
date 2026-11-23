
namespace PartManagement.Application.Contracts.Part.Commands
{
    public partial class EditPartCommand : CreatePartCommand
    {
        public long Id { get; set; }

        public bool IsSystemAdmin { get; set; }
        public string PartNumber { get; set; }
        public string NewPartNumber { get; set; }

    }
}
