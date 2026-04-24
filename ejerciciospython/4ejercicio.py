categoria = input("Ingrese categoría (A o B): ")
años = int(input("Ingrese años de servicio: "))

if categoria == "A":
    if años >= 5:
        sueldo = 3000
    else:
        sueldo = 2500
else:
    if años >= 5:
        sueldo = 2000
    else:
        sueldo = 1500

print("Sueldo final:", sueldo)