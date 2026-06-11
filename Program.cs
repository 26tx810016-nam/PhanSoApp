PhanSo ps1 = new PhanSo(1, 2);  // 1/2 

PhanSo ps2 = new PhanSo(1, 3);  // 1/3 

  

Console.WriteLine($"ps1 = {ps1}"); 

Console.WriteLine($"ps2 = {ps2}"); 

Console.WriteLine($"ps1 + ps2 = {ps1 + ps2}");  // Ket qua: 5/6 

Console.WriteLine($"ps1 - ps2 = {ps1 - ps2}");  // Ket qua: 1/6 

Console.WriteLine($"ps1 * ps2 = {ps1 * ps2}");  // Ket qua: 1/6 

Console.WriteLine($"ps1 / ps2 = {ps1 / ps2}");  // Ket qua: 3/2 


PhanSo ps3 = new PhanSo(1, 2);  // 1/2 

PhanSo ps4 = new PhanSo(2, 4);  // 2/4 (= 1/2 sau khi rut gon) 

PhanSo ps5 = new PhanSo(1, 3);  // 1/3 

  

Console.WriteLine(ps3 == ps4);  // True  (1/2 == 2/4) 

Console.WriteLine(ps3 != ps5);  // True  (1/2 != 1/3) 

Console.WriteLine(ps5 < ps3);   // True  (1/3 < 1/2) 

Console.WriteLine(ps3 > ps5);   // True  (1/2 > 1/3) 