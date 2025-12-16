using IFSPStore.Domain;
using IFSPStore.Domain.Entities;
using IFSPStore.Repository.Context;
using IFSPStore.Repository.Repository;
using System.Text.Json;
namespace IFSPStore.Test
{
    [TestClass]
    public sealed class RepositoryTest
    {
        [TestMethod]
        public void TestCategory()
        {
            using (var context = new MySqlContext())
            {
                Console.WriteLine("Connected");

                var category1 = new Category("Placa de Vídeo", "");
                var category2 = new Category("Processador", "");
                var category3 = new Category("Placa-mãe", "");

                context.Categories.Add(category1);
                context.Categories.Add(category2);
                context.Categories.Add(category3);
                context.SaveChanges();
                Console.WriteLine("Insert Done!");
            }

            using (var context = new MySqlContext())
            {
                foreach (var cat in context.Categories)
                {
                    Console.WriteLine(JsonSerializer.Serialize(cat));
                }
                Console.WriteLine("List Done!");
            }
        }
        
    }
}
