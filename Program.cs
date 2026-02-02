using System;
using System.Collections.Generic;
using System.Linq;

namespace VektorGenyo
{
    internal class Program
    {
        public struct Vektor3D
        {
            public double X, Y, Z;

            public Vektor3D(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }
        }

        public static Vektor3D SebessegVektor(double yaw, double pitch, double becsapodasiSebesseg)
        {
            double pitchRad = pitch * Math.PI / 180;
            double yawRad = yaw * Math.PI / 180;

            double y = becsapodasiSebesseg * Math.Sin(pitchRad);
            double vSik = becsapodasiSebesseg * Math.Cos(pitchRad);
            double x = vSik * Math.Sin(yawRad);
            double z = vSik * Math.Cos(yawRad);

            return new Vektor3D(x, y, z);
        }

        public static double Hosszusag(Vektor3D vektor)
        {
            return Math.Sqrt(Math.Pow(vektor.X, 2) +
                Math.Pow(vektor.Y, 2) +
                Math.Pow(vektor.Z, 2));
        }

        public static Vektor3D Osszeadok(Vektor3D v1, Vektor3D v2)
        {
            return new Vektor3D(
                v1.X + v2.X,
                v1.Y + v2.Y,
                v1.Z + v2.Z
            );
        }

        public static Vektor3D Kivonok(Vektor3D v1, Vektor3D v2)
        {
            return new Vektor3D(
                v1.X - v2.X,
                v1.Y - v2.Y,
                v1.Z - v2.Z
            );
        }

        public static Vektor3D Skalározok(Vektor3D v, double skalar)
        {
            return new Vektor3D(
                v.X * skalar,
                v.Y * skalar,
                v.Z * skalar
            );
        }

        public static Vektor3D PozicioFrissites(Vektor3D poz, Vektor3D sebessegVektor, double dt)
        {
            Vektor3D elmozdulas = Skalározok(sebessegVektor, dt);
            return Kivonok(poz, elmozdulas);
        }

        public static Vektor3D GravitacioVisszavonas(Vektor3D sebessegVektor, double gravitacio, double dt)
        {
            Vektor3D gravVektor = new Vektor3D(0, gravitacio, 0);
            Vektor3D gravHatas = Skalározok(gravVektor, dt);
            return Kivonok(sebessegVektor, gravHatas);
        }

        public static Vektor3D SzelVisszavonas(Vektor3D sebessegVektor, double szelSebesseg, double szelSzog, double dt, double legellenallas)
        {
            double szelSzogRad = szelSzog * Math.PI / 180;
            Vektor3D szelVektor = new Vektor3D(
                szelSebesseg * Math.Sin(szelSzogRad),
                0,
                szelSebesseg * Math.Cos(szelSzogRad)
            );

            Vektor3D kulonbseg = Kivonok(sebessegVektor, szelVektor);
            Vektor3D hatas = Skalározok(Skalározok(kulonbseg, dt), legellenallas);
            return Osszeadok(sebessegVektor, hatas);
        }

        public static List<Vektor3D> BalliszsztikaVisszafele(
            double yaw,
            double pitch,
            double becsapodasiSebesseg,
            double dt,
            double gravitacio,
            Vektor3D kezdoPozicio,
            double szelSebesseg,
            double szelSzog,
            double legellenallas,
            double torkolatiSebesseg)
        {
            List<Vektor3D> utvonal = new List<Vektor3D>();

            Vektor3D pozicio = kezdoPozicio;
            Vektor3D sebesseg = SebessegVektor(yaw, pitch, becsapodasiSebesseg);

            utvonal.Add(pozicio);

            while (Hosszusag(sebesseg) < torkolatiSebesseg)
            {
                pozicio = PozicioFrissites(pozicio, sebesseg, dt);
                sebesseg = GravitacioVisszavonas(sebesseg, gravitacio, dt);
                sebesseg = SzelVisszavonas(sebesseg, szelSebesseg, szelSzog, dt, legellenallas);

                utvonal.Add(pozicio);
            }

            return utvonal;
        }

        public static void TerkepKirajzolas(List<Vektor3D> utvonal)
        {
            if (utvonal.Count == 0) return;

            const int mapWidth = 50;
            const int mapHeight = 50;
            char[,] terkep = new char[mapHeight, mapWidth];

            for (int i = 0; i < mapHeight; i++)
            {
                for (int j = 0; j < mapWidth; j++)
                {
                    terkep[i, j] = ' ';
                }
            }

            double minX = utvonal.Min(v => v.X);
            double maxX = utvonal.Max(v => v.X);
            double minZ = utvonal.Min(v => v.Z);
            double maxZ = utvonal.Max(v => v.Z);

            double scaleX = (mapWidth - 1) / (maxX - minX);
            double scaleZ = (mapHeight - 1) / (maxZ - minZ);

            for (int i = 0; i < utvonal.Count; i++)
            {
                int mapX = (int)((utvonal[i].X - minX) * scaleX);
                int mapZ = (int)((utvonal[i].Z - minZ) * scaleZ);

                if (mapX >= 0 && mapX < mapWidth && mapZ >= 0 && mapZ < mapHeight)
                {
                    if (i == 0)
                        terkep[mapZ, mapX] = 'A';
                    else if (i == utvonal.Count - 1)
                        terkep[mapZ, mapX] = 'T';
                    else if (terkep[mapZ, mapX] == ' ')
                        terkep[mapZ, mapX] = '.';
                }
            }

            Console.WriteLine("\n--- FELÜLNÉZETI TÉRKÉP ---\n");
            for (int i = mapHeight - 1; i >= 0; i--)
            {
                for (int j = 0; j < mapWidth; j++)
                {
                    Console.Write(terkep[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        public static void EredmenyKiiras(List<Vektor3D> utvonal, double torkolatiSebesseg)
        {
            Console.WriteLine("\n=== BALLISZTIKAI ELEMZÉS ===\n");

            Vektor3D aldozat = utvonal[0];
            Vektor3D lovesz = utvonal[utvonal.Count - 1];

            Console.WriteLine($"BECSAPÓDÁS HELYE (Áldozat):");
            Console.WriteLine($"X = {aldozat.X:F1} m");
            Console.WriteLine($"Y = {aldozat.Y:F1} m");
            Console.WriteLine($"Z = {aldozat.Z:F1} m\n");

            Console.WriteLine($"LÖVÉSZ POZÍCIÓJA:");
            Console.WriteLine($"X = {lovesz.X:F1} m");
            Console.WriteLine($"Y = {lovesz.Y:F1} m (Magasság)");
            Console.WriteLine($"Z = {lovesz.Z:F1} m\n");

            double tavolsag = Math.Sqrt(
                Math.Pow(lovesz.X - aldozat.X, 2) +
                Math.Pow(lovesz.Z - aldozat.Z, 2)
            );

            Console.WriteLine($"Vízszintes távolság: {tavolsag:F1} m");
            Console.WriteLine($"Szimulált lépések száma: {utvonal.Count}");
            Console.WriteLine($"Cél torkolati sebesség: {torkolatiSebesseg} m/s\n");
        }

        static void Main(string[] args)
        {
            Vektor3D becsapodasiPozicio = new Vektor3D(600, 1.5, 300);
            double becsapodasiSebesseg = 750;
            double pitch = -8.15;
            double yaw = 45;
            double gravitacio = -9.81;
            double szelSebesseg = 8;
            double szelSzog = 350;
            double legellenallas = 0.1;
            double torkolatiSebesseg = 820;
            double dt = 0.01;

            List<Vektor3D> utvonal = BalliszsztikaVisszafele(
                yaw,
                pitch,
                becsapodasiSebesseg,
                dt,
                gravitacio,
                becsapodasiPozicio,
                szelSebesseg,
                szelSzog,
                legellenallas,
                torkolatiSebesseg
            );

            EredmenyKiiras(utvonal, torkolatiSebesseg);
            TerkepKirajzolas(utvonal);
        }
    }
}