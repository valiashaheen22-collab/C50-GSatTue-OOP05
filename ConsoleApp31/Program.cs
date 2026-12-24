#region Q1 - Object Copying

// a) What happens when you assign one object variable to another object variable?
//Both variables refer to the same object in memory
//Changes made through one variable can be seen through the other

// b)Does assigning one object to another create a new object? Explain. 
//No, assigning one object variable to another
//only copies the reference without creating a new object

// c) What is the difference between copying an object and copying its reference? 
//Copying an object creates a new object with copied data
//Copying a reference makes both variables refer to the same object

#endregion
#region Q2 - Shallow Copy vs Deep Copy

// a)What is a Shallow Copy?
// A shallow copy creates a new object and copies
//the values of its fields

// b)What is a Deep Copy?
//A deep copy creates a new object and also creates
//separate copies of its nested objects

// c) What happens to reference-type members when a Shallow Copy is created? 
//Both objects share the same reference-type members

// d)What happens to reference-type members when a Deep Copy is created? 
//Each object has its own copy of the nested objects
//Changes in one do not affect the other

// e)Give one situation where Deep Copy would be safer than Shallow Copy.
//Deep copy is safer when copying a shipment
//because changing the copied delivery address
//should not affect the original shipment

#endregion
#region Q3 - Static Members

// a)What is a static field, and how is it different from an instance field?
//A static field belongs to the class and is shared by all objects
// An instance field belongs to each object separately

// b)What is a static method? Can a static method directly access instance members? 
// A static method belongs to the class
//It cannot directly access instance members
// It needs an object to access them

// c) What is a static constructor, and when is it executed? 
//A static constructor initializes static members
//It runs automatically only once before the first object
//is created or a static member is accessed

// d) What is a static class? Can you create an object from a static class? 

//A static class contains only static members
//We cannot create an object from a static class

#endregion
#region Q4 - Extension Methods

// a)What is an Extension Method?
 An extension method adds new functionality to an existing
 class without changing its original code

// b) What keyword must be used in the first parameter of an extension method? 
The "this" keyword must be used before the first parameter

// c) Where must an extension method be declared?
 It must be a static method inside a top level
nongeneric static class

// d) Can an extension method access private members of the class it extends?
 No an extension method cannot directly access
private members of the class it extends

#endregion