using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryPlatform.Exceptions
{
    internal class InvalidReviewException : Exception
    {
        public InvalidReviewException(string message) : base(message)
        {
            
        }
    }
}
