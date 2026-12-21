using System.Security.Cryptography;
using FluentValidation;
using YGKobim.Application.Abstractions.Persistence;
using YGKobim.Application.Common.Results;
using YGKobim.Application.Common.Text;
using YGKobim.Application.Common.Validation;
using YGKobim.Domain.Businesses;

namespace YGKobim.Application.Businesses;

public sealed class BusinessService(
    IBusinessRepository businessRepository,
    ICategoryRepository categoryRepository,
    IDistrictRepository districtRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    IValidator<CreateBusinessCommand> validator
)
{
    public async Task<Result<CreateBusinessResponse>> CreateBusinessAsync(
        Guid ownerUserId,
        CreateBusinessCommand command,
        CancellationToken cancellationToken
    )
    {
        var validation = await validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
        {
            return validation.ToError();
        }

        if (!await categoryRepository.SubcategoryExistsAsync(command.CategoryId, cancellationToken))
        {
            return BusinessErrors.InvalidCategory;
        }

        if (!await districtRepository.ExistsInCityAsync(command.Address.DistrictId, command.Address.CityId, cancellationToken))
        {
            return BusinessErrors.InvalidDistrict;
        }

        var slug = SlugGenerator
            .Generate(command.Name, BusinessConstraints.SlugMaxLength, fallback: "isletme");

        if (await businessRepository.SlugExistsAsync(slug, cancellationToken))
        {
            slug = $"{slug}-{RandomNumberGenerator.GetString("abcdefghijklmnopqrstuvwxyz0123456789", 4)}";
        }

        var businessAddress = BusinessAddress.Create(
            cityId: command.Address.CityId,
            districtId: command.Address.DistrictId,
            neighborhood: command.Address.Neighborhood,
            addressLine: command.Address.AddressLine,
            postalCode: command.Address.PostalCode,
            latitude: command.Address.Latitude,
            longitude: command.Address.Longitude
        );

        var business = Business.Create(
            command.Name,
            slug,
            categoryId: command.CategoryId,
            address: businessAddress,
            phone: command.Phone,
            ownerUserId,
            timeProvider.GetUtcNow()
        );

        businessRepository.Add(business);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateKeyException)
        {
            return BusinessErrors.SlugConflict;
        }

        return CreateBusinessResponse.From(business);
    }
}
