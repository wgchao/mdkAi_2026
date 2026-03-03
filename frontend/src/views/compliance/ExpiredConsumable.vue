<template>
  <div class="expired-consumable-container">
    <h2>过期耗材管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="耗材名称">
          <el-input v-model="searchForm.name" placeholder="请输入耗材名称"></el-input>
        </el-form-item>
        <el-form-item label="过期状态">
          <el-select v-model="searchForm.status" placeholder="请选择过期状态">
            <el-option label="已过期" value="expired"></el-option>
            <el-option label="即将过期" value="expiring"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="过期日期">
          <el-date-picker
            v-model="searchForm.expiryDate"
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
        </el-form-item>
      </el-form>
      <el-table :data="expiredConsumableList" style="width: 100%">
        <el-table-column prop="id" label="耗材ID" width="100"></el-table-column>
        <el-table-column prop="name" label="耗材名称"></el-table-column>
        <el-table-column prop="category" label="分类" width="120"></el-table-column>
        <el-table-column prop="batchNo" label="批次号" width="150"></el-table-column>
        <el-table-column prop="manufactureDate" label="生产日期" width="150"></el-table-column>
        <el-table-column prop="expiryDate" label="过期日期" width="150"></el-table-column>
        <el-table-column prop="stockQuantity" label="库存数量" width="100"></el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="getExpiredStatusType(scope.row.status)">
              {{ getExpiredStatusText(scope.row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
            <el-button size="small" type="danger">处理</el-button>
          </template>
        </el-table-column>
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
  name: '',
  status: '',
  expiryDate: []
})

const expiredConsumableList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.name = ''
  searchForm.status = ''
  searchForm.expiryDate = []
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const getExpiredStatusText = (status) => {
  const statusMap = {
    expired: '已过期',
    expiring: '即将过期'
  }
  return statusMap[status] || status
}

const getExpiredStatusType = (status) => {
  const statusMap = {
    expired: 'danger',
    expiring: 'warning'
  }
  return statusMap[status] || 'info'
}

// 模拟数据
expiredConsumableList.value = [
  {
    id: 1,
    name: '一次性活检钳',
    category: '活检器械',
    batchNo: '20230101',
    manufactureDate: '2023-01-01',
    expiryDate: '2024-01-01',
    stockQuantity: 10,
    status: 'expired'
  },
  {
    id: 2,
    name: '一次性注射针',
    category: '注射器械',
    batchNo: '20230201',
    manufactureDate: '2023-02-01',
    expiryDate: '2024-02-01',
    stockQuantity: 20,
    status: 'expired'
  },
  {
    id: 3,
    name: '一次性胃镜管',
    category: '内镜配件',
    batchNo: '20230301',
    manufactureDate: '2023-03-01',
    expiryDate: '2024-03-01',
    stockQuantity: 15,
    status: 'expiring'
  },
  {
    id: 4,
    name: '消毒棉球',
    category: '消毒用品',
    batchNo: '20230401',
    manufactureDate: '2023-04-01',
    expiryDate: '2024-04-01',
    stockQuantity: 50,
    status: 'expiring'
  }
]

total.value = expiredConsumableList.value.length
</script>

<style scoped>
.expired-consumable-container {
  padding: 20px;
}
</style>