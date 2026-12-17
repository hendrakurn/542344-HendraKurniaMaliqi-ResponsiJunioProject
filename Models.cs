namespace TemplateResponsi;
public abstract class BaseEntity
{
    private int id;
    public int Id
    {
        get => id;
        set => id = value;
    }
    public abstract string GetRingkasan();
}

public class Proyek : BaseEntity
{
    private string namaProyek = string.Empty;
    private string client = string.Empty;
    private int budget;
    public string NamaProyek
    {
        get => namaProyek;
        set => namaProyek = value;
    }
    public string Client
    {
        get => client;
        set => client = value;
    }
    public int Budget
    {
        get => budget;
        set => budget = value;
    }

    public override string GetRingkasan() => $"{NamaProyek} - {Client} (Budget: Rp{Budget:N0})";
}

public abstract class Developer : BaseEntity
{
    private int idProyek; private string namaProyek = string.Empty; private string namaDev = string.Empty;
    private string statusKontrak = string.Empty; private int fiturSelesai; private int jumlahBug; public int IdProyek
    {
        get => idProyek; set => idProyek = value;
    }
    public string NamaProyek
    {
        get => namaProyek; set => namaProyek = value;
    }
    public string NamaDev
    {
        get => namaDev; set => namaDev = value;
    }
    public string StatusKontrak
    {
        get => statusKontrak; set => statusKontrak = value;
    }
    public int FiturSelesai
    {
        get => fiturSelesai; set => fiturSelesai = value;
    }

    public int JumlahBug
    {
        get => jumlahBug; set => jumlahBug = value;
    }

 

    public abstract double HitungSkorPerforma();
    public abstract double HitungTotalGaji();

    public override string GetRingkasan() => $"{NamaDev} [{StatusKontrak}] - {NamaProyek}";
}

public class DeveloperFulltime : Developer
{
    public override double HitungSkorPerforma()
    {
        return (FiturSelesai * 10.0) - (JumlahBug * 5.0);
    }
    public override double HitungTotalGaji()
    {
        return 5_000_000 + HitungSkorPerforma() * 20_000;
    }
}

public class DeveloperFreelance : Developer
{
    public override double HitungSkorPerforma()
    {
        return (100*(1-((2*JumlahBug)/(3*FiturSelesai))));
    }
    public override double HitungTotalGaji()
    {   
        int gaji = 0;
        if (HitungSkorPerforma() >= 80)
        {
            gaji = 500_000 * FiturSelesai;
        }
        else if (HitungSkorPerforma() <80 && HitungSkorPerforma() >= 50)
        {
            gaji = 400_000 * FiturSelesai;
        }
        else if (HitungSkorPerforma() < 50)
        {
            gaji = 250_000 * FiturSelesai;
        } else
        {
            MessageBox.Show("fitur selesai atau bug invalid");
        }

        return gaji;
    }
}
