using System;

namespace Common
{
 public partial class Name
    {
        public static Name Parse(string name)
        {
            var parts = name.Split(' ');
            if (parts.Length != 3)
            {
                throw new ArgumentException($"Name must have three parts. Received name \"{name}\" which has {parts.Length} parts.");
            }

            return new Name
            {
                FirstName = parts[0],
                MiddleName = parts[1],
                LastName = parts[2]
            };
        }

        public string FullName => string.Join(" ", FirstName, MiddleName, LastName);
    }   
}
