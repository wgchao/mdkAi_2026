<template>
  <div class="log-container">
    <h2>系统日志管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="操作人">
          <el-input v-model="searchForm.username" placeholder="请输入操作人"></el-input>
        </el-form-item>
        <el-form-item label="操作类型">
          <el-select v-model="searchForm.operationType" placeholder="请选择操作类型">
            <el-option label="登录" value="login"></el-option>
            <el-option label="新增" value="add"></el-option>
            <el-option label="编辑" value="edit"></el-option>
            <el-option label="删除" value="delete"></el-option>
            <el-option label="查询" value="query"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="操作时间">
          <el-date-picker
            v-model="searchForm.operationTime"
            type="daterange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            style="width: 240px"
          ></el-date-picker>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="warning">导出</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="logList" style="width: 100%">
        <el-table-column prop="id" label="日志ID" width="100"></el-table-column>
        <el-table-column prop="username" label="操作人" width="120"></el-table-column>
        <el-table-column prop="operationType" label="操作类型" width="120">
          <template #default="scope">
            <el-tag :type="getOperationTypeTagType(scope.row.operationType)">
              {{ getOperationTypeText(scope.row.operationType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="operationDesc" label="操作描述"></el-table-column>
        <el-table-column prop="ipAddress" label="IP地址" width="150"></el-table-column>
        <el-table-column prop="operationTime" label="操作时间" width="180"></el-table-column>
      </el-table>
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        class="mt-4"
      ></el-pagination>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

const searchForm = reactive({
  username: '',
  operationType: '',
  operationTime: []
})

const logList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.username = ''
  searchForm.operationType = ''
  searchForm.operationTime = []
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const getOperationTypeText = (type) => {
  const typeMap = {
    login: '登录',
    add: '新增',
    edit: '编辑',
    delete: '删除',
    query: '查询'
  }
  return typeMap[type] || type
}

const getOperationTypeTagType = (type) => {
  const typeMap = {
    login: 'info',
    add: 'success',
    edit: 'warning',
    delete: 'danger',
    query: 'primary'
  }
  return typeMap[type] || 'info'
}

// 模拟数据
logList.value = [
  {
    id: 1,
    username: 'admin',
    operationType: 'login',
    operationDesc: '用户登录系统',
    ipAddress: '192.168.1.100',
    operationTime: '2024-01-01 08:00:00'
  },
  {
    id: 2,
    username: 'user1',
    operationType: 'add',
    operationDesc: '新增耗材分类',
    ipAddress: '192.168.1.101',
    operationTime: '2024-01-01 09:30:00'
  },
  {
    id: 3,
    username: 'user2',
    operationType: 'edit',
    operationDesc: '编辑耗材信息',
    ipAddress: '192.168.1.102',
    operationTime: '2024-01-01 10:15:00'
  },
  {
    id: 4,
    username: 'admin',
    operationType: 'delete',
    operationDesc: '删除过期耗材',
    ipAddress: '192.168.1.100',
    operationTime: '2024-01-01 11:00:00'
  },
  {
    id: 5,
    username: 'user1',
    operationType: 'query',
    operationDesc: '查询库存信息',
    ipAddress: '192.168.1.101',
    operationTime: '2024-01-01 14:20:00'
  }
]

total.value = logList.value.length
</script>

<style scoped>
.log-container {
  padding: 20px;
}
</style>