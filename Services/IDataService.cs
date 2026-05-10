using AutoSalon.WebApi.Models;

namespace AutoSalon.WebApi.Services
{
    public interface IDataService
    {
        List<object> FormatAppointments(List<ServiceAppointment> appointments);
    }
}