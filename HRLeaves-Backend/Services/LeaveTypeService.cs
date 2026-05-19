using HRLeaves.Data;
using HRLeaves.DTOs;
using HRLeaves.Models;
using Microsoft.EntityFrameworkCore;

namespace HRLeaves.Services
{
    public class LeaveTypeService(AppDbContext db) : ILeaveTypeService
    {
        public async Task<IEnumerable<LeaveTypeDto>> GetAllAsync()
        {
            return await db.LeaveTypes
                .Where(lt => lt.IsActive)
                .Select(lt => MapToDto(lt))
                .ToListAsync();
        }

        public async Task<LeaveTypeDto?> GetByIdAsync(int id)
        {
            var lt = await db.LeaveTypes.FindAsync(id);
            return lt is null ? null : MapToDto(lt);
        }

        public async Task<LeaveTypeDto> CreateAsync(CreateLeaveTypeDto dto)
        {
            var leaveType = new LeaveType
            {
                Name = dto.Name,
                Description = dto.Description,
                DefaultDays = dto.DefaultDays,
                IsAccrued = dto.IsAccrued,
                AccrualRatePerMonth = dto.AccrualRatePerMonth,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.LeaveTypes.Add(leaveType);
            await db.SaveChangesAsync();
            return MapToDto(leaveType);
        }

        public async Task<LeaveTypeDto?> UpdateAsync(int id, UpdateLeaveTypeDto dto)
        {
            var lt = await db.LeaveTypes.FindAsync(id);
            if (lt is null) return null;

            lt.Name = dto.Name;
            lt.Description = dto.Description;
            lt.DefaultDays = dto.DefaultDays;
            lt.IsAccrued = dto.IsAccrued;
            lt.AccrualRatePerMonth = dto.AccrualRatePerMonth;
            lt.IsActive = dto.IsActive;

            await db.SaveChangesAsync();
            return MapToDto(lt);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lt = await db.LeaveTypes.FindAsync(id);
            if (lt is null) return false;
            lt.IsActive = false;          // soft delete
            await db.SaveChangesAsync();
            return true;
        }

        private static LeaveTypeDto MapToDto(LeaveType lt) => new(
            lt.Id, lt.Name, lt.Description, lt.DefaultDays,
            lt.IsAccrued, lt.AccrualRatePerMonth, lt.IsActive);
    }
}
