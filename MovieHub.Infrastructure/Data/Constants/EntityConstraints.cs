using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Infrastructure.Data.Constants
{
    public static class EntityConstraints
    {
        public static class ReviewContsraints
        {
            public const int RateMinValue = 0;
            public const int RateMaxValue = 10;

            public const int ContentMaxLength = 5000;
        }

        public static class ImageConstraints
        {
            public const int URLMaxLength = 150;
        }

        public static class GenreConstraints
        {
            public const int GenreNameMaxLength = 20;
        }

        public static class CrewConstraints
        {
            public const int NameMaxLength = 70;
            public const int JobMaxLength = 50;

        }

        public static class MovieConstraints
        {
            public const int TitleMaxLength = 100;
            public const int DescriptionMaxLength = 5000;
            public const int TaglineMaxLength = 500;
            public const int ProductionCompanyMaxLength = 100;
            public const int CountryMaxLength = 70;
            public const int LanguageMaxLenth = 5;
            public const int MinDurationInMinutes = 0;
            public const int MaxDurationInMinutes = 240;
            public const int MaxCertificationLength = 6;
        }

        public static class UserConstraints
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 30;
            public const int UserNameMinLength = 5;
            public const int UserNameMaxLength = 20;
            public const int EmailMinLength = 10;
            public const int EmailMaxLength = 60;
        }
    }
}
