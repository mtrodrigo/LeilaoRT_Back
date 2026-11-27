using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class CreateItemCostsResult
    {
        public bool Success { get; private set; }
        public ItemCost? ItemCost { get; private set; }
        public CreateItemCostError Error { get; private set; }

        public static CreateItemCostsResult CreateSuccess(ItemCost itemCost)
        {
            if (itemCost == null)
            {
                throw new ArgumentNullException(nameof(itemCost));
            }
            return new CreateItemCostsResult
            {
                Success = true,
                ItemCost = itemCost,
                Error = CreateItemCostError.None
            };
        }

        public static CreateItemCostsResult CreateFailure(CreateItemCostError error)
        {
            if (error == CreateItemCostError.None)
            {
                throw new ArgumentException(nameof(error));
            }
            return new CreateItemCostsResult
            {
                Success = false,
                ItemCost = null,
                Error = error
            };

        }
    }
}
