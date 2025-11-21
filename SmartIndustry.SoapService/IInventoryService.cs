using CoreWCF;

namespace SmartIndustry.SoapService
{
    [ServiceContract]
    public interface IInventoryService
    {
        [OperationContract]
        Task<string> CheckStock(string partCode);

        [OperationContract]
        Task<bool> UpdateStock(string partCode, int quantityChange);
    }
}