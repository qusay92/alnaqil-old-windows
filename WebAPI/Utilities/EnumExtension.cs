using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using WebAPI.Models;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Utilities
{
    public class EnumExtension
    {

        public string SwitchCarType(int value)
        {
            switch (value)
            {
                case (int)CarType.Car:
                    return "car";
                case (int)CarType.Van:
                    return "van";
                default:
                    return "car";
            }
        }

        public string SwitchCarStatus(int value)
        {
            switch (value)
            {
                case (int)CarStatus.BoughtNew:
                    return "boughtnew";
                case (int)CarStatus.Loaded:
                    return "loaded";
                case (int)CarStatus.Arrived:
                    return "arrived";
                default:
                    return "boughtnew";
            }
        }

        public string SwitchPaperStatus(int value)
        {
            switch (value)
            {
                case (int)PaperStatus.Ready:
                    return "ready";
                case (int)PaperStatus.Waiting:
                    return "waiting";
                case (int)PaperStatus.Retrieval:
                    return "retrieval";
                default:
                    return "ready";
            }
        }

        public string SwitchBuyType(int value)
        {
            switch (value)
            {
                case (int)BuyType.PurchasePrice:
                    return "purchaseprice";
                case (int)BuyType.SeaFreight:
                    return "seafreight";
                case (int)BuyType.InnerFreight:
                    return "innerfreight";
                case (int)BuyType.Fees:
                    return "fees";
                case (int)BuyType.PurchaseOrder:
                    return "purchaseorder";
                case (int)BuyType.Commission:
                    return "commission";
                case (int)BuyType.CustomsClearance:
                    return "customsclearance";
                case (int)BuyType.StorageFees:
                    return "storagefees";
                case (int)BuyType.Other:
                    return "other";
                default:
                    return "purchaseprice";
            }
        }

        public string SwitchContainerStatus(int value)
        {
            switch (value)
            {
                case (int)ContainerStatus.AwaitingLoad:
                    return "awaitingload";
                case (int)ContainerStatus.Departured:
                    return "departured";
                case (int)ContainerStatus.Arrived:
                    return "arrived";
                default:
                    return "awaitingload";
            }
        }

        public StatusHook<string, string> SwitchStatusByDate(DateTime? departureDate, DateTime? arrivalDate, bool isAuto = false)
        {
            StatusHook<string, string> result = new StatusHook<string, string>()
            {
                Status = !isAuto ? "awaitingload" : "boughtnew",
                Color = ""
            };

            if (departureDate.HasValue)
            {
                if (departureDate.Value <= DateTime.Now)
                {
                    result.Status = !isAuto ? "departured" : "loaded";
                    result.Color = "#cedaff";
                }
            }

            if (arrivalDate.HasValue)
            {
                if (arrivalDate.Value <= DateTime.Now)
                {
                    result.Status = !isAuto ? "arrived" : "arrived";
                    result.Color = "#b3ffc8";
                }
            }

            return result;
        }

        public bool SwitchConditionalCarStatus(Auto c, int carStatus)
        {
            switch ((CarStatus)carStatus)
            {
                case CarStatus.BoughtNew:
                    {
                        return (c.ContainerId == null || (c.Container.DepartureDate > DateTime.Now && c.Container.ArrivalDate > DateTime.Now));
                    }
                case CarStatus.Loaded:
                    {
                        return (c.ContainerId != null && c.Container.DepartureDate <= DateTime.Now && c.Container.ArrivalDate > DateTime.Now);
                    }
                case CarStatus.Arrived:
                    {
                        return (c.ContainerId != null && c.Container.ArrivalDate <= DateTime.Now);
                    }
                default:
                    return true;
            }
        }

        public bool SwitchConditionalContainerStatus(Container c, int containerStatus)
        {
            switch ((ContainerStatus)containerStatus)
            {
                case ContainerStatus.AwaitingLoad:
                    {
                        return ((c.DepartureDate > DateTime.Now && c.ArrivalDate > DateTime.Now));
                    }
                case ContainerStatus.Departured:
                    {
                        return (c.DepartureDate <= DateTime.Now && c.ArrivalDate > DateTime.Now);
                    }
                case ContainerStatus.Arrived:
                    {
                        return (c.ArrivalDate <= DateTime.Now);
                    }
                default:
                    return true;
            }
        }
    }
}
