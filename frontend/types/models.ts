/** Contratos alineados con la API JustEat (JSON camelCase). */

export interface Restaurant {
  id: number
  name: string
  address: string
  stars: number
}

export interface Menu {
  id: number
  restaurantId: number
  dishNumber: number
  name: string
  price: number
}

export interface User {
  username: string
  email: string
  password?: string
}

export interface Pedido {
  id: number
  restaurantId: number
  dishNumber: number
  price: number
  username: string
}

export interface MessageResponse {
  message: string
}

export interface RestaurantListResponse {
  restaurants: Restaurant[]
}

export interface MenuListResponse {
  menus: Menu[]
}

export interface PedidoListResponse {
  pedidos: Pedido[]
}
