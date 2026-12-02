
using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    // HTTP no guarda estado: este servicio mantiene en memoria el carrito
    // del alquiler entre páginas (select -> create -> detail).
    public class AlquilerMaterialStateContainer
    {
        public AlquilerForCreateDTO Alquiler { get; private set; } = new AlquilerForCreateDTO()
        {
            Materiales = new List<AlquilerItemDTO>()
        };

        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        // Paso 3 del flujo básico: añadir material al carrito y actualizar precio
        public void AddMaterialToAlquiler(MaterialParaAlquilarDTO material, int cantidad = 1)
        {
            if (cantidad <= 0) return;

            var existingItem = Alquiler.Materiales.FirstOrDefault(m => m.IdMaterial == material.IdMaterial);
            if (existingItem == null)
            {
                if (cantidad > material.Cantidad) return;   // no hay stock suficiente
                Alquiler.Materiales.Add(new AlquilerItemDTO()
                {
                    IdMaterial = material.IdMaterial,
                    NombreMaterial = material.Nombre,
                    TipoMaterial = material.TipoMaterial,
                    TipoDeporte = material.TipoDeporte,
                    Precio = material.Precio,
                    Cantidad = cantidad
                });
            }
            else if (existingItem.Cantidad + cantidad <= material.Cantidad)
            {
                existingItem.Cantidad += cantidad;
            }
            ComputePrecioTotal();
        }

        // Paso 5: el cliente indica la cantidad de cada material
        public void UpdateCantidad(AlquilerItemDTO item, int nuevaCantidad)
        {
            if (nuevaCantidad <= 0)
                Alquiler.Materiales.Remove(item);
            else
                item.Cantidad = nuevaCantidad;
            ComputePrecioTotal();
        }

        // Flujo alternativo 4: borrar materiales del carrito y actualizar precio
        public void RemoveMaterialFromAlquiler(AlquilerItemDTO item)
        {
            Alquiler.Materiales.Remove(item);
            ComputePrecioTotal();
        }

        public void ClearAlquilerCart()
        {
            Alquiler.Materiales.Clear();
            ComputePrecioTotal();
        }

        // Precio = precio unitario x cantidad (en este caso de uso NO va por días)
        private void ComputePrecioTotal()
        {
            Alquiler.PrecioTotal = Alquiler.Materiales.Sum(m => m.Precio * m.Cantidad);
            NotifyStateChanged();
        }

        // Se llama desde CreateAlquiler después de que la API guarde el alquiler
        public void AlquilerProcessed()
        {
            Alquiler = new AlquilerForCreateDTO()
            {
                Materiales = new List<AlquilerItemDTO>()
            };
            NotifyStateChanged();
        }
    }
}