using GridEquipmentManager.API.Data;
using GridEquipmentManager.API.DTOs;
using GridEquipmentManager.API.Models;
using Microsoft.EntityFrameworkCore;


namespace GridEquipmentManager.API.Services
{
    public class EquipmentService
    {
        private readonly AppDbContext _context;
        public EquipmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Equipment>> GetAllEquipmentsAsync()
        {
            return await _context.Equipments.ToListAsync();
        }

        public async Task<Equipment?> GetEquipmentByIdAsync(int id)
        {
            return await _context.Equipments.FindAsync(id);
        }
        public async Task<Equipment> AddEquipmentAsync(EquipmentDto equipmentDto)
        {
            var equipment = new Equipment
            {
                Name = equipmentDto.Name,
                Type = equipmentDto.Type,
                VoltageKV = equipmentDto.VoltageKV,
                Status = equipmentDto.Status,
                Location = equipmentDto.Location,
                LastInspection = equipmentDto.LastInspection
            };
            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();
            return equipment;
        }
        public async Task <bool> DeleteEquipmentAsync(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment == null) return false;
            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}