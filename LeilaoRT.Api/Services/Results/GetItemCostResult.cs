using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class GetItemCostsResult
    {
        public bool Success { get; private set; }
        public List<ItemCost> Costs { get; private set; } = new List<ItemCost>();
        public GetItemCostsError Error { get; private set; }

        public static GetItemCostsResult CreateSuccess(List<ItemCost> costs)
        {
            if (costs == null)
            {
                throw new ArgumentNullException(nameof(costs));
            }
            return new GetItemCostsResult
            {
                Success = true,
                Costs = costs,
                Error = GetItemCostsError.None
            };
        }

        public static GetItemCostsResult CreateFailure(GetItemCostsError error)
        {
            if (error == GetItemCostsError.None)
            {
                throw new ArgumentException(nameof(error));
            }
            return new GetItemCostsResult
            {
                Success = false,
                Costs = new List<ItemCost>(),
                Error = error
            };
        }
    }
}
