print("=== Menú de operaciones ===")
print("1. Calcular área de un círculo")
print("2. Calcular área de un cuadrado")
print("3. Calcular área de un triángulo")
print("4. Salir")

opcion = int(input("Seleccione una opción (1-4): "))

match opcion:  # equivalente a switch en Python 3.10+
    case 1:
        print("Área círculo = π * r^2")

    case 2:
        print("Área cuadrado = lado * lado")

    case 3:
        print("Área triángulo = (base * altura) / 2")

    case 4:
        print("Saliendo del programa...")

    case _:
        print("Opción inválida. Ingresa un número del 1 al 4.")