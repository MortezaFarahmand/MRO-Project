using System;

namespace PartManagement.Application.Contracts.Inventory.Putaway.Commands
{
    public class CancelPutawayCommand
    {
        public long PutawayId { get; set; }
    }
}
