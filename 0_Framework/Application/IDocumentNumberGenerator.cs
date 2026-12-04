namespace _0_Framework.Application
{
    public interface IDocumentNumberGenerator
    {
        /// <summary>
        /// مثال: documentType = "SM" → SM-2026-000123
        /// organizationId خالی یعنی شمارندهٔ سراسری با کلید صفر.
        /// </summary>
        string Next(string documentType, long? organizationId = null);
    }
}