using System;
namespace MyFirstApp;

public class CustomException : Exception
{
    public CustomException()
    {
        
    }
    public CustomException(string message) : base(message)
    {
        
    }
}
