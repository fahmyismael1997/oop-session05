namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Q1  Object Copying 
            //a) What happens when you assign one object variable to another object variable? 

            //it just assign a referance only i mean 2 object point the same object at memory (heap)

            //b) Does assigning one object to another create a new object? Explain.

            //no,it just 2 referances hold same address

            //c) What is the difference between copying an object and copying its reference ?

            //copying an object we need to make a copy same values at an another object
            //copyong an reference we hold same object but with aliace name any changes at one it make at anothe object we have 2 names to the same value at memory  
            #endregion


            #region Question 2
            // Q2 Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?

            //Shallow copy is copy all the value types of object to another object but reference types or nested object it is same mean any change is arrive to the 2 objects   

            //b) What is a Deep Copy?

            //Deep copy is copy all values and reference types in a new object or another object and can make any changes its make at the object without any affacte on another object

            //c) What happens to reference-type members when a Shallow Copy is created?

            //The reference remains shared between the objects

            //d) What happens to reference-type members when a Deep Copy is created?

            //The object will have a cloned copy of it

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //To have a completely separate version from the original that I can edit without affecting another version
            #endregion
        }
    }
}
