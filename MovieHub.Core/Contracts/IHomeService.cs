using MovieHub.Core.Models.HomeViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieHub.Core.Contracts
{
    public interface IHomeService
    {
        public void ContactUs(ContactUsViewModel viewModel);
    }
}
