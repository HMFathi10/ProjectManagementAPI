using Xunit;
using ProjectManagementAPI.Application.Commands;
using ProjectManagementAPI.Application.Validators;
using FluentValidation.TestHelper;

namespace ProjectManagementAPI.Tests.Unit.Validators
{
    public class CreateProjectCommandValidatorTests
    {
        private readonly CreateProjectCommandValidator _validator;

        public CreateProjectCommandValidatorTests()
        {
            _validator = new CreateProjectCommandValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Name_Is_Empty()
        {
            var command = new CreateProjectCommand { Name = string.Empty };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Should_Have_Error_When_Name_Exceeds_Maximum_Length()
        {
            var command = new CreateProjectCommand { Name = new string('a', 101) };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Fact]
        public void Should_Have_Error_When_Description_Is_Empty()
        {
            var command = new CreateProjectCommand { Description = string.Empty };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Description);
        }

        [Fact]
        public void Should_Have_Error_When_Budget_Is_Negative()
        {
            var command = new CreateProjectCommand { Budget = -100 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Budget);
        }

        [Fact]
        public void Should_Have_Error_When_Budget_Exceeds_Maximum_Value()
        {
            var command = new CreateProjectCommand { Budget = 1000001 };
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Budget);
        }

        [Fact]
        public void Should_Not_Have_Error_When_All_Fields_Are_Valid()
        {
            var command = new CreateProjectCommand
            {
                Name = "Valid Project Name",
                Description = "Valid project description",
                Budget = 50000
            };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1000)]
        [InlineData(1000000)]
        public void Should_Not_Have_Error_When_Budget_Is_Within_Range(decimal budget)
        {
            var command = new CreateProjectCommand
            {
                Name = "Valid Project Name",
                Description = "Valid project description",
                Budget = budget
            };
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveValidationErrorFor(x => x.Budget);
        }
    }
}