using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using System.Text.Json;

namespace GymManagementG04.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext gymDbContext ,string SeedPath ,CancellationToken ct = default)
        {
            try
            {
                if (!gymDbContext.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", SeedPath);
                    gymDbContext.Plans.AddRange(plans);
                    await gymDbContext.SaveChangesAsync(ct);


                }

                //if (!gymDbContext.Members.Any())
                //{
                //    var members = LoadDataFromJsonFile<Member>("members.json", SeedPath);
                //    gymDbContext.Members.AddRange(members);
                //    await gymDbContext.SaveChangesAsync(ct);


                //}

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                throw;

            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName , string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName );
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($" seed file not found {filePath}");
            }


           var jsonData= File.ReadAllText(filePath);

            var option = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
           

         return   JsonSerializer.Deserialize<IEnumerable<T>>(jsonData, option) ?? [] ;
            

        }


    }
}
