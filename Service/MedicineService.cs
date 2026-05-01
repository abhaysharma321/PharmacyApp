using PharmacyApp.Models;
using System.Text.Json;

namespace PharmacyApp.Service
{
    public class MedicineService
    {
        private readonly string filePath = "Data/Medicines.json";

        public List<Medicine> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Medicine>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Medicine>>(json);
        }

        public void Add(Medicine medicine)
        {
            var list = GetAll();
            list.Add(medicine);

            var json = JsonSerializer.Serialize(list);
            File.WriteAllText(filePath, json);
        }
    }
}
