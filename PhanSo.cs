public class PhanSo 

{ 

    public int TuSo  { get; private set; } 

    public int MauSo { get; private set; } 


    public PhanSo(int tuSo, int mauSo) 

    { 

        if (mauSo == 0) 

            throw new ArgumentException("Mau so khong duoc bang 0!"); 

        // Xu ly dau: dua dau am len tu so 

        if (mauSo < 0) { tuSo = -tuSo; mauSo = -mauSo; } 

        int ucln = UCLN(Math.Abs(tuSo), mauSo); 

        TuSo  = tuSo  / ucln; 

        MauSo = mauSo / ucln; 

    } 


    private static int UCLN(int a, int b) 

    { 

        while (b != 0) { int t = b; b = a % b; a = t; } 

        return a; 

    } 


    public PhanSo RutGon() 

    { 

        return new PhanSo(TuSo, MauSo); // Constructor da tu dong rut gon 

    } 


    public override string ToString() 

    { 

        if (MauSo == 1) return TuSo.ToString(); 

        return $"{TuSo}/{MauSo}"; 

    } 


    //Toan tu cong, tru, nhan
    public static PhanSo operator + (PhanSo a, PhanSo b) 

    { 

        int tuSo = a.TuSo * b.MauSo + b.TuSo * a.MauSo; 

        int mauSo = a.MauSo * b.MauSo; 

        return new PhanSo(tuSo, mauSo); 

    }

    public static PhanSo operator + (PhanSo a, int b) 

    { 

        return a + new PhanSo(b, 1); 

    }

    public static PhanSo operator - (PhanSo a, PhanSo b) 

    { 

        int tuSo = a.TuSo * b.MauSo - b.TuSo * a.MauSo; 

        int mauSo = a.MauSo * b.MauSo; 

        return new PhanSo(tuSo, mauSo); 

    }

    public static PhanSo operator * (PhanSo a, PhanSo b) 

    { 

        int tuSo = a.TuSo * b.TuSo; 

        int mauSo = a.MauSo * b.MauSo; 

        return new PhanSo(tuSo, mauSo); 

    }

    public static PhanSo operator / (PhanSo a, PhanSo b) 

    { 

        if (b.TuSo == 0) 

            throw new ArgumentException("Khong the chia cho phan so co tu so bang 0!"); 

        int tuSo = a.TuSo * b.MauSo; 

        int mauSo = a.MauSo * b.TuSo; 

        return new PhanSo(tuSo, mauSo); 

    }

    //Toan tu so sanh: ==, !=, <, >
    public static bool operator == (PhanSo a, PhanSo b) 

    { 

        return a.TuSo * b.MauSo == b.TuSo * a.MauSo; 

    }

    public static bool operator != (PhanSo a, PhanSo b) 

    { 

        return !(a == b); 

    }

    public static bool operator < (PhanSo a, PhanSo b) 

    { 

        return a.TuSo * b.MauSo < b.TuSo * a.MauSo; 

    }

    public static bool operator > (PhanSo a, PhanSo b) 

    { 

        return a.TuSo * b.MauSo > b.TuSo * a.MauSo; 

    } 

    public override bool Equals(object? obj)
    {
        //Check null va kieu du lieu (3-in-1 pattern matching)
        if (obj is PhanSo other)
            return this == other;
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(TuSo, MauSo);
    }
} 