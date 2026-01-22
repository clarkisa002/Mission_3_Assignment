using System;

namespace FoodBankInventory
{
    /// <summary>
    /// Represents a food item in the food bank inventory.
    /// Stores the name, category, quantity, and expiration date of the item.
    /// </summary>
    public class FoodItem
    {
        // Properties for the food item
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }

        /// <summary>
        /// Constructor to create a new FoodItem with all required information.
        /// </summary>
        /// <param name="name">The name of the food item (e.g., "Canned Beans")</param>
        /// <param name="category">The category of the food item (e.g., "Canned Goods")</param>
        /// <param name="quantity">The quantity of items in stock</param>
        /// <param name="expirationDate">The expiration date of the food item</param>
        public FoodItem(string name, string category, int quantity, DateTime expirationDate)
        {
            Name = name;
            Category = category;
            Quantity = quantity;
            ExpirationDate = expirationDate;
        }

        /// <summary>
        /// Checks if the food item is expired based on the current date.
        /// </summary>
        /// <returns>True if the item is expired, false otherwise</returns>
        public bool IsExpired()
        {
            return DateTime.Now > ExpirationDate;
        }

        /// <summary>
        /// Checks if the food item will expire within the specified number of days.
        /// </summary>
        /// <param name="days">Number of days to check</param>
        /// <returns>True if expiring within the specified days, false otherwise</returns>
        public bool IsExpiringSoon(int days)
        {
            return !IsExpired() && (ExpirationDate - DateTime.Now).Days <= days;
        }

        /// <summary>
        /// Returns a formatted string representation of the food item.
        /// </summary>
        /// <returns>A string containing all food item details</returns>
        public override string ToString()
        {
            string status = "";
            if (IsExpired())
            {
                status = " [EXPIRED]";
            }
            else if (IsExpiringSoon(7))
            {
                status = " [EXPIRING SOON]";
            }

            return $"Name: {Name}, Category: {Category}, Quantity: {Quantity}, " +
                   $"Expiration Date: {ExpirationDate:MM/dd/yyyy}{status}";
        }
    }
}
