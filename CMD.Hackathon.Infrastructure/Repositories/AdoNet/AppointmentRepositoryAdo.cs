using CMD.Hackathon.Domain.Entities;
using CMD.Hackathon.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMD.Hackathon.Application.Services;

namespace CMD.Hackathon.Infrastructure.Repositories.AdoNet
{
    public class AppointmentRepositoryAdo : IAppointmentRepository
    {
        private readonly string _connectionString;

        public AppointmentRepositoryAdo(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task AddAsync(Appointment appointment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"INSERT INTO Appointments
                                (Id, PatientName, Gender, DateOfBirth, Age, DoctorId, ClinicId, DateTime, Reason)
                                VALUES
                                (@Id, @PatientName, @Gender, @DateOfBirth, @Age, @DoctorId, @ClinicId, @DateTime, @Reason)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", appointment.Id);
                    cmd.Parameters.AddWithValue("@PatientName", appointment.PatientName);
                    cmd.Parameters.AddWithValue("@Gender", appointment.Gender.ToString()); // store enum as string
                    cmd.Parameters.AddWithValue("@DateOfBirth", appointment.DateOfBirth);
                    cmd.Parameters.AddWithValue("@Age", appointment.Age);
                    cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                    cmd.Parameters.AddWithValue("@ClinicId", appointment.ClinicId);
                    cmd.Parameters.AddWithValue("@DateTime", appointment.DateTime);
                    cmd.Parameters.AddWithValue("@Reason", appointment.Reason);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public Task<bool> DoctorHasOverlapAsync(Guid doctorId, DateTime dateTime)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            var appointments = new List<Appointment>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = "SELECT * FROM Appointments";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            appointments.Add(new Appointment
                            {
                                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                                PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                                Gender = Enum.Parse<Gender>(reader.GetString(reader.GetOrdinal("Gender"))),
                                DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                                Age = reader.GetInt32(reader.GetOrdinal("Age")),
                                DoctorId = reader.GetGuid(reader.GetOrdinal("DoctorId")),
                                ClinicId = reader.GetGuid(reader.GetOrdinal("ClinicId")),
                                DateTime = reader.GetDateTime(reader.GetOrdinal("DateTime")),
                                Reason = reader.GetString(reader.GetOrdinal("Reason"))
                            });
                        }
                    }
                }
            }

            return appointments;
        }

        public async Task<Appointment?> GetByIdAsync(Guid id)
        {
            const string query = "SELECT * FROM Appointments WHERE Id = @Id";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (!reader.Read()) return null;

            return new Appointment
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                DoctorId = reader.GetGuid(reader.GetOrdinal("DoctorId")),
                ClinicId = reader.GetGuid(reader.GetOrdinal("ClinicId")),
                DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
                DateTime = reader.GetDateTime(reader.GetOrdinal("DateTime")),
                Reason = reader.GetString(reader.GetOrdinal("Reason"))
                // Map other fields as needed
            };
        }
    }
}
