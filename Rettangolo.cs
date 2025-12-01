using System;

public class Rettangolo: FiguraPiana
{

	

	public int CalcolaArea()
	{
		base.Area = base.Base * base.Altezza;
		return base.Area;
    }	


}
