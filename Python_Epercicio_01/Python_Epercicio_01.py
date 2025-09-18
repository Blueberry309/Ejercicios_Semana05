PrecioP =int (input("Ingrese el precio del producto elegido:"))
print("Ingrese su codigo de descuento:")
Codigo = int (input ("[1]Estudiante [2]Empleado [3]Cliente frecuente"))
Descuento=0
if (Codigo==1):
    Descuento=0.1
elif (Codigo ==2):
    Descuento=0.15
elif (Codigo==3):
    Descuento=0.20
else:
    print("Este codigo no es valido")

PrecioF = PrecioP-(PrecioP * Descuento);
if PrecioP >500:
        print("Como su compra supera los $500, le daremos un 5% adicional")
        PrecioF -= PrecioF * 0.05

print("Precio original del producto:", PrecioP)
print("Descuento aplicado:", str(int(Descuento * 100)) + "%")
print(f"El precio final es: {PrecioF:.2f}")
    