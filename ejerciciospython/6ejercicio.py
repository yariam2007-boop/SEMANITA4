promedio = float(input("Ingrese su promedio (0-20): "))

if promedio < 0 or promedio > 20:
    print("Valor inválido")
elif promedio < 10:
    print("Deficiente")
elif promedio < 14:
    print("Regular")
elif promedio < 18:
    print("Bueno")
else:
    print("Excelente")