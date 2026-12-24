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
 A shallow copy creates a new object and copies
the values of its fields

// b)What is a Deep Copy?
 A deep copy creates a new object and also creates
 separate copies of its nested objects

// c) What happens to reference-type members when a Shallow Copy is created? 
 Both objects share the same reference-type members

// d)What happens to reference-type members when a Deep Copy is created? 
 Each object has its own copy of the nested objects
 Changes in one do not affect the other

// e)Give one situation where Deep Copy would be safer than Shallow Copy.
 Deep copy is safer when copying a shipment
 because changing the copied delivery address
 should not affect the original shipment

#endregion