using AutoMapper;
using MediatR;
using ProjectManagementAPI.Application.DTOs;
using ProjectManagementAPI.Domain.Entities;
using ProjectManagementAPI.Domain.Interfaces;

namespace ProjectManagementAPI.Application.Commands
{
    public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
        {
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Priority = Enum.Parse<Priority>(request.Priority),
                Budget = request.Budget,
                OwnerId = request.OwnerId,
                CreatedBy = request.OwnerId.ToString()
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            var projectWithDetails = await _unitOfWork.Projects.GetProjectWithDetailsAsync(project.Id);
            return _mapper.Map<ProjectDto>(projectWithDetails);
        }
    }

    public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ProjectDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(request.Id);
            if (project == null)
                throw new KeyNotFoundException($"Project with ID {request.Id} not found");

            project.Name = request.Name;
            project.Description = request.Description;
            project.StartDate = request.StartDate;
            project.EndDate = request.EndDate;
            project.Status = Enum.Parse<ProjectStatus>(request.Status);
            project.Priority = Enum.Parse<Priority>(request.Priority);
            project.Budget = request.Budget;
            project.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.SaveChangesAsync();

            var projectWithDetails = await _unitOfWork.Projects.GetProjectWithDetailsAsync(project.Id);
            return _mapper.Map<ProjectDto>(projectWithDetails);
        }
    }

    public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProjectCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(request.Id);
            if (project == null)
                return false;

            await _unitOfWork.Projects.DeleteAsync(project);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}