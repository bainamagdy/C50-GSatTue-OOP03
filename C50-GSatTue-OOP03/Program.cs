using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSatTue_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  PART01,Q01
            //Q1 Overloading, Overriding, and Binding
            //a) What is the difference between Method Overloading and Method Overriding?
            //Method Overloading: Creating more than one method with the same name but with different parameters(different number, types, or order of parameters).
            //Method Overriding: Changing the implementation of an inherited method in a derived class.

            //b) What is the difference between Static Binding and Dynamic Binding?
            //Static binding happens at compile time, such as method overloading.
            //Dynamic binding happens at runtime, such as method overriding and interface method implementation





            #endregion


            #region PART01,Q02
            //a) What is the purpose of the sealed keyword when applied to a class?
            // The sealed keyword prevents other classes from inheriting from a class, so its implementation cannot be extended or changed through inheritance

            //b) What is the difference between a sealed class and a sealed method?
            //Sealed Class: A sealed class cannot be inherited.
            //Sealed Method: A sealed method can be inherited, but it cannot be overridden in further derived classes.

            //c) Can a sealed method be overridden? Why?
            //no, it can't because the keyword sealed prevent derived  classes from  override it 


            #endregion
        }
    }
}
