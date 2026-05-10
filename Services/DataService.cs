using AutoSalon.WebApi.Models;

namespace AutoSalon.WebApi.Services
{
    public class DataService : IDataService
    {
        public List<object> FormatAppointments(List<ServiceAppointment> appointments)
        { 
            return appointments.Select(a => new
            {
                a.Id,
                a.Date,
                a.Description,

                
                Status = a.Status == "Запланировано" ? "Ожидает" : (a.Status ?? "Не указан"),

                
                CarBrand = a.Car?.Brand ?? "Нет авто",
                CarModel = a.Car?.Model ?? "",
                CarYear = a.Car?.Year ?? 0,

               
                OwnerName = a.Car?.Client?.FullName ?? "Клиент не найден",
                OwnerPhone = a.Car?.Client?.Phone ?? "Нет телефона"
            })
            .Cast<object>() 
            .ToList();
        }

        public List<string> GetClientNames(List<Client> clients)
        {
            return clients.Select(c => c.FullName).ToList();
        }
    }
}