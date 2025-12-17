using BaglanCarCare.Application.DTOs;
using BaglanCarCare.Application.Interfaces.Repositories;
using BaglanCarCare.Application.Interfaces.Services;
using BaglanCarCare.Application.Wrappers;
using BaglanCarCare.Domain.Entities;
using BaglanCarCare.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BaglanCarCare.Application.Services
{
    public class OrderManager : IOrderService
    {
        private readonly IGenericRepository<ServiceTransaction> _transRepo;
        private readonly IGenericRepository<Customer> _custRepo;
        private readonly IGenericRepository<Vehicle> _vehicleRepo;
        private readonly IGenericRepository<Personnel> _personnelRepo;

        public OrderManager(
            IGenericRepository<ServiceTransaction> transRepo,
            IGenericRepository<Customer> custRepo,
            IGenericRepository<Vehicle> vehicleRepo,
            IGenericRepository<Personnel> personnelRepo)
        {
            _transRepo = transRepo;
            _custRepo = custRepo;
            _vehicleRepo = vehicleRepo;
            _personnelRepo = personnelRepo;
        }

        // 1. LIST
        public async Task<ServiceResponse<List<OrderListDto>>> GetAllOrdersAsync()
        {
            var data = await _transRepo.GetAllAsync();

            var dtoList = data.OrderByDescending(x => x.TransactionDate).Select(x => new OrderListDto
            {
                Id = x.Id,
                CustomerInfo = x.Vehicle?.Customer != null ? x.Vehicle.Customer.FirstName + " " + x.Vehicle.Customer.LastName : "Bilinmiyor",
                CustomerPhone = x.Vehicle?.Customer?.PhoneNumber ?? "-",
                VehicleInfo = x.Vehicle != null ? x.Vehicle.Brand + " " + x.Vehicle.Model : "Araç Silinmiş",
                Plate = x.Vehicle?.PlateNumber ?? "-",
                TotalPrice = x.TotalPrice,
                Status = x.Status.ToString(),
                StatusTr = x.Status switch
                {
                    TransactionStatus.Pending => "Bekliyor",
                    TransactionStatus.InProgress => "İşlemde",
                    TransactionStatus.Completed => "Tamamlandı",
                    TransactionStatus.Cancelled => "İptal",
                    _ => "Bilinmiyor"
                },
                Date = x.TransactionDate,
                PersonnelNames = x.Personnels != null && x.Personnels.Any()
                    ? string.Join(", ", x.Personnels.Select(p => p.FirstName))
                    : "Atanmadı",
                SummaryList = x.TransactionItems.Select(i =>
                    $"{i.Name} - {i.SelectedParts}").ToList()
            }).ToList();

            return new ServiceResponse<List<OrderListDto>>(dtoList);
        }

        // 2. CREATE
        public async Task<ServiceResponse<int>> CreateOrderAsync(CreateOrderDto r)
        {
            // Müşteri
            var customer = (await _custRepo.GetAsync(c => c.PhoneNumber == r.CustomerPhone)).FirstOrDefault();
            if (customer == null)
            {
                customer = new Customer
                {
                    FirstName = r.CustomerName,
                    LastName = "",
                    PhoneNumber = r.CustomerPhone,
                    Email = r.CustomerEmail
                };
                await _custRepo.AddAsync(customer);
            }

            // Araç
            var vehicle = (await _vehicleRepo.GetAsync(v => v.PlateNumber == r.PlateNumber)).FirstOrDefault();
            if (vehicle == null)
            {
                vehicle = new Vehicle
                {
                    PlateNumber = r.PlateNumber,
                    Brand = r.Brand,
                    Model = r.Model,
                    Color = r.Color,
                    Year = int.TryParse(r.Year, out int y) ? y : 0,
                    CustomerId = customer.Id
                };
                await _vehicleRepo.AddAsync(vehicle);
            }

            // İşlem
            var transaction = new ServiceTransaction
            {
                VehicleId = vehicle.Id,
                TransactionDate = r.Date.ToUniversalTime(),
                AppointmentDate = r.Date.ToUniversalTime(),
                TotalPrice = r.TotalPrice,
                Description = "Sipariş Kaydı",
                Status = TransactionStatus.Pending,
                PaymentMethod = r.PaymentMethod == "Kredi Kartı" ? PaymentMethod.CreditCard : PaymentMethod.Cash,
                PaymentStatus = r.IsPaid ? PaymentStatus.Paid : PaymentStatus.Unpaid,
                Personnels = new List<Personnel>(),
                TransactionItems = new List<ServiceTransactionItem>()
            };

            // Personel
            if (r.PersonnelId > 0)
            {
                var staff = await _personnelRepo.GetByIdAsync(r.PersonnelId);
                if (staff != null) transaction.Personnels.Add(staff);
            }

            // Hizmet Kalemleri
            if (r.SelectedServices != null)
            {
                foreach (var item in r.SelectedServices)
                {
                    transaction.TransactionItems.Add(new ServiceTransactionItem
                    {
                        Category = item.Category,
                        Name = item.Product + (string.IsNullOrEmpty(item.Spec) ? "" : $" ({item.Spec})"),
                        SelectedParts = item.Part,
                        Price = item.Price
                    });
                }
            }

            await _transRepo.AddAsync(transaction);
            return new ServiceResponse<int>(transaction.Id);
        }

        // 3. UPDATE
        public async Task<ServiceResponse<bool>> UpdateOrderDetailsAsync(UpdateOrderDto r)
        {
            var list = await _transRepo.GetAllAsync();
            var transaction = list.FirstOrDefault(x => x.Id == r.OrderId);

            if (transaction == null)
                return new ServiceResponse<bool>("Sipariş bulunamadı.", false);

            if (!string.IsNullOrEmpty(r.Description)) transaction.Description = r.Description;
            transaction.Status = (TransactionStatus)r.StatusId;

            transaction.Personnels.Clear();
            if (r.PersonnelIds != null && r.PersonnelIds.Any())
            {
                var newStaff = await _personnelRepo.GetAsync(p => r.PersonnelIds.Contains(p.Id));
                foreach (var staff in newStaff) transaction.Personnels.Add(staff);
            }

            await _transRepo.UpdateAsync(transaction);
            return new ServiceResponse<bool>(true);
        }

        // 4. DELETE
        public async Task<ServiceResponse<bool>> DeleteOrderAsync(int id)
        {
            var entity = await _transRepo.GetByIdAsync(id);
            if (entity == null) return new ServiceResponse<bool>("Sipariş bulunamadı", false);
            await _transRepo.DeleteAsync(entity);
            return new ServiceResponse<bool>(true);
        }

        // 5. SEARCH
        public async Task<ServiceResponse<CustomerVehicleSearchDto>> SearchByPhoneOrPlateAsync(string text)
        {
            var vehicle = (await _vehicleRepo.GetAsync(v => v.PlateNumber == text)).FirstOrDefault();
            if (vehicle != null)
            {
                var owner = await _custRepo.GetByIdAsync(vehicle.CustomerId);
                return new ServiceResponse<CustomerVehicleSearchDto>(new CustomerVehicleSearchDto
                {
                    Found = true,
                    Plate = vehicle.PlateNumber,
                    Brand = vehicle.Brand,
                    Model = vehicle.Model,
                    CustomerName = owner != null ? owner.FirstName + " " + owner.LastName : "",
                    Phone = owner?.PhoneNumber ?? ""
                });
            }
            var customer = (await _custRepo.GetAsync(c => c.PhoneNumber == text)).FirstOrDefault();
            if (customer != null)
            {
                return new ServiceResponse<CustomerVehicleSearchDto>(new CustomerVehicleSearchDto
                {
                    Found = true,
                    CustomerName = customer.FirstName + " " + customer.LastName,
                    Phone = customer.PhoneNumber
                });
            }
            return new ServiceResponse<CustomerVehicleSearchDto>(new CustomerVehicleSearchDto { Found = false });
        }
    }
}