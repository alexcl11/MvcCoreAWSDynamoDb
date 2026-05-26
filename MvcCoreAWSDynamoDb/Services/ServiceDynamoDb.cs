using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using MvcCoreAWSDynamoDb.Models;

namespace MvcCoreAWSDynamoDb.Services
{
    public class ServiceDynamoDb
    {
        private IDynamoDBContext context;
        public ServiceDynamoDb(IDynamoDBContext context)
        {
            this.context = context;
        }
        public async Task<List<Coche>> GetCochesAsync()
        {
            ITable tabla = this.context.GetTargetTable<Coche>();
            //LAS BBDD NO SQL NO SABEN SI QUEREMOS UNO, DOS O TODOS
            var scanOptions  = new ScanOperationConfig();
            var result = tabla.Scan(scanOptions);
            // RESULTS SON OBJETOS DOCUMENT
            //QUEREMOS RECUPERAR TODOS
            List<Document> data = await result.GetNextSetAsync();
            //REALIZAMOS LA CONVERSION UTILIZANDO EL Context
            List<Coche> cars = this.context.FromDocuments<Coche>(data).ToList();
            return cars;
        }
        public async Task CreateCocheAsync(Coche car)
        {
            await this.context.SaveAsync<Coche>(car);
        }
        public async Task DeleteCocheAsync(int idCoche)
        {
            await this.context.DeleteAsync<Coche>(idCoche);
        }
        public async Task<Coche> FindCocheAsync(int idCoche)
        {
            return await this.context.LoadAsync<Coche>(idCoche);
        }
        public async Task<List<Coche>> GetCochesMarcaAsync(string marca)
        {
            List<ScanCondition> conditions = new List<ScanCondition>();
            conditions.Add
            (new ScanCondition("Marca", ScanOperator.Equal, marca));
            List<Coche> cars = await
            this.context.ScanAsync<Coche>(conditions)
            .GetRemainingAsync();
            return cars;
        }
    }
}
