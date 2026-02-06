using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class MaterialBL
    {
        public List<Material> ListarMaterial(int idcurso) 
        { 
        
            return MaterialDAL.ListarMaterial(idcurso);
        }

        public int New(Material material) 
        { 
        
            return MaterialDAL.CrearNuevoMaterial(material);
        }
        public int ProximoId() 
        { 
            return MaterialDAL.ProximoId();
        }

        public int Modificar(Material material)   
        { 
            return MaterialDAL.ActualizarMaterial(material);
        
        }

        public int Eliminar(int IdMaterial)
        {
            return MaterialDAL.EliminarMaterial(IdMaterial);

        }
    }
}
