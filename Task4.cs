using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples
{
    namespace InterfaceSegregationPrinciple
    {
        interface IItem
        {
            void ApplyDiscount(String discount);
            void ApplyPromocode(String promocode);
            void SetColor(byte color);
            void SetSize(byte size);
            void SetPrice(double price);
        }
    }

    namespace InterfaceSegregationPrincipleFixed
    {

        interface IPrice
        {
            void SetPrice(double price);
        }

        interface IDiscount
        {
            void ApplyDiscount(String discount);
            void ApplyPromocode(String promocode);
        }

        interface ISizeColor
        {
            void SetColor(byte color);
            void SetSize(byte size);
        }

        class Book : IPrice, IDiscount
        {
            public void SetPrice(double price) { }
            public void ApplyDiscount(String discount) { }
            public void ApplyPromocode(String promocode) { }
        }

        class Outerwear : IPrice, IDiscount, ISizeColor
        {
            public void SetPrice(double price) { }
            public void ApplyDiscount(String discount) { }
            public void ApplyPromocode(String promocode) { }
            public void SetColor(byte color) { }
            public void SetSize(byte size) { }
        }
    }
}
