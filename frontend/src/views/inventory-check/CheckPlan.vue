<template>
  <div class="check-plan-container">
    <h2>盘点计划管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="计划名称">
          <el-input v-model="searchForm.name" placeholder="请输入计划名称"></el-input>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="searchForm.status" placeholder="请选择状态">
            <el-option label="未开始" value="pending"></el-option>
            <el-option label="进行中" value="in_progress"></el-option>
            <el-option label="已完成" value="completed"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增盘点计划</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="checkPlanList" style="width: 100%">
        <el-table-column prop="id" label="计划编号" width="120"></el-table-column>
        <el-table-column prop="name" label="计划名称"></el-table-column>
        <el-table-column prop="checkType" label="盘点类型" width="120"></el-table-column>
        <el-table-column prop="startDate" label="开始日期" width="150"></el-table-column>
        <el-table-column prop="endDate" label="结束日期" width="150"></el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="scope.row.status === 'pending' ? 'info' : scope.row.status === 'in_progress' ? 'warning' : 'success'">
              {{ scope.row.status === 'pending' ? '未开始' : scope.row.status === 'in_progress' ? '进行中' : '已完成' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="creator" label="创建人" width="120"></el-table-column>
        <el-table-column label="操作" width="180" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
            <el-button size="small" type="success" v-if="scope.row.status === 'pending'">开始</el-button>
            <el-button size="small" type="danger">删除</el-button>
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
  status: ''
})

const checkPlanList = ref([])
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
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const handleAdd = () => {
  // 打开新增对话框
  console.log('新增盘点计划')
}

// 模拟数据
checkPlanList.value = [
  {
    id: 'CP001',
    name: '2024年1月月度盘点',
    checkType: '月度盘点',
    startDate: '2024-01-30',
    endDate: '2024-01-31',
    status: 'pending',
    creator: '张三'
  },
  {
    id: 'CP002',
    name: '2023年年度盘点',
    checkType: '年度盘点',
    startDate: '2023-12-25',
    endDate: '2023-12-31',
    status: 'completed',
    creator: '李四'
  },
  {
    id: 'CP003',
    name: '重点耗材盘点',
    checkType: '专项盘点',
    startDate: '2024-01-15',
    endDate: '2024-01-20',
    status: 'in_progress',
    creator: '王五'
  }
]

total.value = checkPlanList.value.length
</script>

<style scoped>
.check-plan-container {
  padding: 20px;
}
</style>