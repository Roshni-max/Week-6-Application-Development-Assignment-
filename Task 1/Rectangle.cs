// Rectangle class to store length and breadth
// and calculate area, perimeter, and show details
public class Rectangle
{
    // Private fields
    private double length;
    private double breadth;

    // Expression-bodied property for Length
    public double Length
    {
        get => length;          // returns the value of length
        set => length = value;  // sets the value of length
    }

    // Expression-bodied property for Breadth
    public double Breadth
    {
        get => breadth;          // returns the value of breadth
        set => breadth = value;  // sets the value of breadth
    }

    // Expression-bodied method to calculate area
    public double GetArea() => length * breadth;

    // Expression-bodied method to calculate perimeter
    public double GetPerimeter() => 2 * (length + breadth);

    // Expression-bodied method to return details in string form
    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";
}
