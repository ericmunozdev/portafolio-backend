using System.Globalization;

namespace Portafolio.Infrastructure.Common
{
    public static class CurriculumComparers
    {
        /// <summary>
        /// Comparador alfabético con cultura española, equivalente al
        /// <c>localeCompare('es')</c> que usa el frontend.
        /// </summary>
        public static readonly StringComparer Spanish =
            StringComparer.Create(CultureInfo.GetCultureInfo("es"), ignoreCase: false);
    }
}
