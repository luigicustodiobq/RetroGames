import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import RotaProtegida from './components/RotaProtegida'
import FormularioJogo from './pages/Administracao/FormularioJogo'
import Jogos from './pages/Administracao/Jogos'
import Pedidos from './pages/Administracao/Pedidos'
import Genero from './pages/Auxiliares/Genero'
import Plataforma from './pages/Auxiliares/Plataforma'
import Cadastro from './pages/Cadastro/Cadastro'
import Carrinho from './pages/Carrinho/Carrinho'
import Catalogo from './pages/Catalogo/Catalogo'
import DetalheJogo from './pages/DetalheJogo/DetalheJogo'
import DetalhePedido from './pages/DetalhePedido/DetalhePedido'
import Login from './pages/Login/Login'
import MeusPedidos from './pages/MeusPedidos/MeusPedidos'
import NaoEncontrada from './pages/NaoEncontrada'

function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        {/* Rotas públicas */}
        <Route path="/" element={<Catalogo />} />
        <Route path="/jogos/:id" element={<DetalheJogo />} />
        <Route path="/login" element={<Login />} />
        <Route path="/cadastro" element={<Cadastro />} />

        {/* Área do cliente: exige login */}
        <Route element={<RotaProtegida />}>
          <Route path="/carrinho" element={<Carrinho />} />
          <Route path="/meus-pedidos" element={<MeusPedidos />} />
          {/* C06: dono do pedido ou administrador (a API confere) */}
          <Route path="/pedidos/:id" element={<DetalhePedido />} />
        </Route>

        {/* Administração: só para o perfil Administrador */}
        <Route path="/admin" element={<RotaProtegida somenteAdministrador />}>
          <Route index element={<Navigate to="/admin/jogos" replace />} />
          <Route path="jogos" element={<Jogos />} />
          <Route path="jogos/novo" element={<FormularioJogo />} />
          <Route path="jogos/:id/editar" element={<FormularioJogo />} />
          <Route path="plataformas" element={<Plataforma />} />
          <Route path="generos" element={<Genero />} />
          <Route path="pedidos" element={<Pedidos />} />
        </Route>

        <Route path="*" element={<NaoEncontrada />} />
      </Route>
    </Routes>
  )
}

export default App
