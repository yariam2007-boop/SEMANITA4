parcial = float(input("Ingrese nota de parcial: "))
final = float(input("Ingrese nota de final: "))
p1 = float(input("Ingrese práctica 1: "))
p2 = float(input("Ingrese práctica 2: "))
p3 = float(input("Ingrese práctica 3: "))

prom_prac = (p1 + p2 + p3 - min(p1, p2, p3)) / 2
prom_final = (parcial + final + prom_prac) / 3

print("Promedio final:", round(prom_final, 2))

if prom_final >= 18:
    print("Excelente")
elif prom_final >= 14:
    print("Bueno")
elif prom_final >= 10:
    print("Regular")
else:
    print("Deficiente")