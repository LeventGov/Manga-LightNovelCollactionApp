using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Helpers
{
    public static class PublicationStatusHelper
    {
        public static string ToNL(string status)
        {
            return status?.Trim().ToUpperInvariant() switch
            {
                "RELEASING" => "Lopend",
                "NOT_YET_RELEASED" => "Lopend",
                "ON_HOLD" => "Pauze",
                "HIATUS" => "Pauze",
                "PAUSED" => "Pauze",
                "CANCELLED" => "Geannuleerd",
                "FINISHED" => "Voltooid",
                "ENDED" => "Voltooid",
                "LOPEND" => "Lopend",
                "VOLTOOID" => "Voltooid",
                _ => "Onbekend"
            };
        }
        public static string ToApi(string nl)
        {
            return nl?.Trim().ToUpperInvariant() switch
            {
                "LOPEND" => "RELEASING",
                "VOLTOOID" => "FINISHED",
                "PAUZE" => "HIATUS",
                "GEANNULEERD" => "CANCELLED",
                _ => "RELEASING"
            };
        }
    }
}
