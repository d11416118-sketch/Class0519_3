using System;
using System.Numerics;
public interface IName
{
	public string GetName();

}
public interface Person : IName
{
	public string GetName()
	{
		return "Person";
	}
}



public class Student : IName
{
	public string GetName()
	{
		return "Student";
	}
}











