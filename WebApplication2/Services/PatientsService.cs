using kolokwium.Exceptions;
using Microsoft.EntityFrameworkCore;
using WebApplication2.DTOs;
using WebApplication2.Infrastructure;
using WebApplication2.Models;

namespace WebApplication2.Services;

public class PatientsService(MasterContext ctx): IPatientsService {
    public async Task<ICollection<PatientResponse>> GetAllAsync(string? search, CancellationToken cancellation) {
        return await ctx
            .Patients.Where(e => search == null || e.FirstName.Contains(search) || e.LastName.Contains(search))
            .Select(e => new PatientResponse(e.Pesel, e.FirstName, e.LastName,e.Age,(e.Sex ? "Female": "Male"),
                e.Admissions.Select(a => 
                    new AdmissionResponse(a.Id,a.AdmissionDate
                        ,a.DischargeDate
                        , new WardsResponse(a.Ward.Id,a.Ward.Name,a.Ward.Description))).ToList(),
                e.BedAssignments.Select(x => 
                    new BedAssignmentsResponse(x.Id,x.From,x.To
                        ,new BedResponse(x.Bed.Id
                            ,new BedTypeResponse(x.Bed.BedTypeId,x.Bed.BedType.Name,x.Bed.BedType.Description)
                            ,new RoomResponse(x.Bed.Room.Id,x.Bed.Room.HasTv
                                ,new WardsResponse(x.Bed.Room.Ward.Id,x.Bed.Room.Ward.Name,x.Bed.Room.Ward.Description))))).ToList()
                )).ToListAsync(cancellation);
    }

    public async Task AddBedAssignmentAsync(string pesel, BedAssignmentsRequest request, CancellationToken cancellation) {
        if (request.From >= request.To)
        {
            throw new ConflictException(
                 "Beginning must be earlier than end date."
            );
        }
        
        var patient = await ctx.Patients
            .FirstOrDefaultAsync(p => p.Pesel == pesel);

        if (patient == null)
        {
            throw new NotFoundException(
                $"Patient with {pesel} not found."
            );
        }
        var freebed = await ctx.Beds
            .Where(b =>
                b.BedType.Name == request.BedType &&
                b.Room.Ward.Name == request.Ward)
            .FirstOrDefaultAsync(b =>
                    !ctx.BedAssignments.Any(ba =>
                        ba.BedId == b.Id &&
                        ba.From < request.To &&
                        (ba.To == null || ba.To > request.From)),
                cancellation);
        
        if (freebed == null) {
            throw new NotFoundException(
                $"No available beds found."
            );
        }
        
        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = freebed.Id,
            From = request.From,
            To = request.To
        };

        ctx.BedAssignments.Add(assignment);

        await ctx.SaveChangesAsync(cancellation);
    }
    
}