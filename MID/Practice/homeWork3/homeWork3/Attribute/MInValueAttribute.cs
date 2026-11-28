using Microsoft.AspNetCore.Mvc;

namespace homeWork3.Attribute
{
    public class MInValueAttribute : Controller
    {
        private int minvalue;
        public MinValueAttribute(int mv)
        {
            minvalue = mv;
        }

        public override bool IsValid (object? value)
        {
            if (value is int a)
            {
                if (a < minvalue)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }
    }
}
