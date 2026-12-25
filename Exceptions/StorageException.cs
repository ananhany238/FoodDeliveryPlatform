using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryPlatform.Exceptions
{
    internal class StorageException : Exception
    {
        public StorageException(string message) : base(message)

        {
        }
    }
}
