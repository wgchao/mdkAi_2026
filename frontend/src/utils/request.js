import axios from 'axios'

// 响应拦截器
const service = axios.create({
  baseURL: 'http://localhost:5191',
  timeout: 10000
})

// 请求拦截器
service.interceptors.request.use(
  (config) => {
    // 暂时不添加token，因为登录之前还没有token
    return config
  },
  (error) => {
    console.error('请求错误:', error)
    return Promise.reject(error)
  }
)

// 响应拦截器
service.interceptors.response.use(
  (response) => {
    const res = response.data
    // 检查响应是否是标准化格式（包含code字段）
    if (res.code !== undefined) {
      if (res.code !== 200) {
        console.error('响应错误:', res.message)
        return Promise.reject(new Error(res.message || 'Error'))
      }
      return res.data
    } else {
      // 响应不是标准化格式，直接返回（适用于直接返回对象的API）
      return res
    }
  },
  (error) => {
    console.error('响应错误:', error)
    // 从响应数据中获取错误消息
    let errorMessage = '请求失败'
    if (error.response) {
      errorMessage = error.response.data?.message || error.message || '请求失败'
    } else {
      errorMessage = error.message || '请求失败'
    }
    return Promise.reject(new Error(errorMessage))
  }
)

export default service