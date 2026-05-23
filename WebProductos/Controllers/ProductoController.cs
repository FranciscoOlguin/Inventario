using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebProductos.Datos;
using WebProductos.Models;

namespace WebProductos.Controllers
{
    public class ProductoController : Controller
    {
        // GET: Producto
        public ActionResult Index()
        {   //creamos una lista vacia
            List<E_Producto> productos = new List<E_Producto>();
            try
            {
                //Creamos un objeto de la Capa de datos para usar sus metodos
                D_Producto datos = new D_Producto();
                //Obtener la lista de productos
                 productos = datos.ObtenerProductos();
                //pasamos los productos como modelo a la vista
                return View("Consulta", productos);

            }
            catch (Exception ex)
            {
                TempData["error"] = ex.Message;
                return View("Consulta", productos);
            }

          
        }

        [HttpGet]
        public ActionResult Agregar()
        {
            return View("VistaAgregar");
        }
        [HttpPost]
        public ActionResult Agregar(E_Producto producto)
        {
            //Creamos un objeto de la Capa de datos para usar sus metodos
            D_Producto datos = new D_Producto();
            //validaciones
            string validaciones = "";
            if (producto.Descripcion.Count() < 4)
                validaciones += "La <b>descripcion</b> debe ser de almenos de 5 caracteres <br>";
            if (producto.Precio <= 0)
                validaciones += "El <b> Precio </b> debe ser mayor a 0 <br>";
            if (producto.FechaIngreso > DateTime.Today)
                validaciones += "La <b> Fecha de Ingreso </b> no puede ser posterior a hoy <br>";
            if (validaciones != string.Empty)
            {
                //No Paso la validacion, no agregamos, mostraos mensaje con la validacion
                TempData["validaciones"] = validaciones;
                return View("VistaAgregar");
            }
            else
            {
                //Paso la validacion entonces agregamos
                datos.AgregarProducto(producto);
                TempData["mensaje"] = $"El producto {producto.Descripcion} se registro correctamente";
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public ActionResult Editar(int idProducto)
        {
            //Creamos un objeto de la capa de datos
            D_Producto datos = new D_Producto();
            //obtener el producto
            E_Producto producto = datos.ObtenerProductoPorId(idProducto);
            //pasamos el producto a la vista con el modelo
            return View("VistaEditar", producto);
        }

        [HttpPost]
        public ActionResult Editar(E_Producto producto)
        {
            //Creamos un objeto de la capa de datos
            D_Producto datos = new D_Producto();
            datos.EditarProducto(producto);
            TempData["mensaje"] = $"El producto con ID {producto.idProducto} se modifico correctamente";
            return RedirectToAction("Index");
        }

        public ActionResult Eliminar(int idProducto)
        {
            //Creamos un objeto de la capa de datos
            D_Producto datos = new D_Producto();
            datos.EliminarProducto(idProducto);
            TempData["mensaje"] = $"El producto con ID {idProducto} se elimino correctamente";
            return RedirectToAction("Index");
        }
    }
}