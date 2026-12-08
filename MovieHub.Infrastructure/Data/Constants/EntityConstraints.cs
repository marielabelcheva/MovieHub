using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Constants
{
    internal static class EntityConstraints
    {
        internal static class ReviewContsraints
        {
            internal const int RateMinValue = 0;
            internal const int RateMaxValue = 10;

            internal const int ContentMaxLength = 5000;
        }

        internal static class ImageConstraints
        {
            internal const int URLMaxLength = 150;
        }

        internal static class GenreConstraints
        {
            internal const int GenreNameMaxLength = 20;
        }

        internal static class CrewConstraints
        {
            internal const int NameMaxLength = 70;
            internal const int JobMaxLength = 50;

        }

        internal static class MovieConstraints
        {
            internal const int TitleMaxLength = 100;
            internal const int DescriptionMaxLength = 5000;
            internal const int TaglineMaxLength = 200;
            internal const int ProductionCompanyMaxLength = 100;
            internal const int CountryMaxLength = 70;
            internal const int LanguageMaxLenth = 5;
            internal const int MinDurationInMinutes = 5;
            internal const int MaxDurationInMinutes = 240;
        }
    }
}
