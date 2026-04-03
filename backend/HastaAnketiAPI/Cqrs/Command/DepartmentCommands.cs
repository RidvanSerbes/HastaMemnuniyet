using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreateDepartmentCommand(string Name, string FloorNumber) : IRequest<Department>;
    public record UpdateDepartmentCommand(int Id, string Name, string FloorNumber) : IRequest<Department?>;
    public record DeleteDepartmentCommand(int Id) : IRequest<bool>;

    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Department>
    {
        private readonly HospitalDbContext _context;
        public CreateDepartmentCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Department> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = new Department { Name = request.Name, FloorNumber = request.FloorNumber };
            _context.Departments.Add(department);
            await _context.SaveChangesAsync(cancellationToken);
            return department;
        }
    }

    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Department?>
    {
        private readonly HospitalDbContext _context;
        public UpdateDepartmentCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Department?> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _context.Departments.FindAsync(new object[] { request.Id }, cancellationToken);
            if (department is null) return null;

            department.Name = request.Name;
            department.FloorNumber = request.FloorNumber;
            await _context.SaveChangesAsync(cancellationToken);
            return department;
        }
    }

    public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeleteDepartmentCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _context.Departments.FindAsync(new object[] { request.Id }, cancellationToken);
            if (department is null) return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
