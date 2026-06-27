import Cookies from 'universal-cookie'


export const getCookie = (name) => {
    const cookies = new Cookies()
    return cookies.get(name)
}

export const setCookie = (name,value,maxAge=100) => {
    const cookies = new Cookies()
    cookies.set(name, value, { path: '/', maxAge:maxAge })
}