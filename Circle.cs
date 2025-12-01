using System;

public class Circle: FiguraPiana
{
	public int CalculateArea()
	{
		base.Area =  ((int)Math.PI * base.Raggio * base.Raggio);
		return base.Area;
    }
}
