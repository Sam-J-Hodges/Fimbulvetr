//this is our interface
//It acts as a socket between two bits of code

//think of it as a type c charger
//it doesn't matter what it is plugged into, as long as :
//it has a type c port.

//we can call this
public interface IClickable
{

    //and then it will look for this peice of code
    //on the other code block
    void OnClick();

    //what happens if it doesn't find it?
}