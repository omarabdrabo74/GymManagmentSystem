using MVC05.Contexts;
using MVC05.Enteties;
using System.Text.Json;

namespace MVC05.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext gymDbContext,string SeedPath,CancellationToken ct = default)
        {
            //check table is empty or not
            try
            {
                if (!gymDbContext.Plans.Any())
                {
                    //seed plan
                    var plans = LoadDataFromJsonFiles<Plan>("plans.json", SeedPath);
                    gymDbContext.Plans.AddRange(plans);
                    await gymDbContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
        }
        private static IEnumerable<T>LoadDataFromJsonFiles<T>(string FileName,string FolderPath)
        {
            var filepath=Path.Combine(FolderPath,FileName);
            if (!File.Exists(filepath))
            {
                throw new FileNotFoundException($"seed file no found {filepath}");
            }
            var jsondata=File.ReadAllText(filepath);
           
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
            };
            //convert json into list
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsondata, options) ?? [];
        }

    }
}
